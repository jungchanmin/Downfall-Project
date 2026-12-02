#!/usr/bin/env python3
"""Unit tests for tools/wiki/build_index.py frontmatter validation.

Run:
  python -m unittest tools/wiki/test_build_index.py
  python tools/wiki/test_build_index.py

Fixtures are written to temporary directories; the real Wiki is not read.
"""

from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import build_index  # noqa: E402

LIFECYCLE = ["DRAFT", "REVIEW", "APPROVED", "IMPLEMENTED", "DEPRECATED"]
LEGACY = ["complete", "wip", "draft", "deprecated"]


def valid_meta(**overrides) -> dict:
    meta = {
        "id": "MECH_Test",
        "title": "Test Document",
        "type": "mechanic",
        "status": "APPROVED",
        "summary": "Test summary.",
    }
    meta.update(overrides)
    return meta


def document(frontmatter: str, body: str = "# Body\n") -> str:
    return f"---\n{frontmatter}---\n\n{body}"


VALID_FRONTMATTER = (
    "id: MECH_Test\n"
    "title: Test Document\n"
    "type: mechanic\n"
    "status: APPROVED\n"
    "summary: Test summary.\n"
)


class TempWikiMixin:
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.root = Path(self._tmp.name) / "Wiki"
        self.root.mkdir()

    def tearDown(self):
        self._tmp.cleanup()

    def write(self, rel: str, text: str) -> Path:
        path = self.root / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")
        return path


class StatusTests(unittest.TestCase):
    def test_lifecycle_statuses_accepted(self):
        for status in LIFECYCLE:
            with self.subTest(status=status):
                self.assertEqual(build_index.validate(valid_meta(status=status)), [])

    def test_legacy_statuses_still_accepted(self):
        for status in LEGACY:
            with self.subTest(status=status):
                self.assertEqual(build_index.validate(valid_meta(status=status)), [])

    def test_complete_and_approved_remain_distinct(self):
        self.assertIn("complete", build_index.LEGACY_STATUS_ICONS)
        self.assertNotIn("complete", build_index.LIFECYCLE_STATUS_ICONS)
        self.assertIn("APPROVED", build_index.LIFECYCLE_STATUS_ICONS)
        self.assertNotIn("APPROVED", build_index.LEGACY_STATUS_ICONS)
        self.assertNotEqual(
            build_index.status_icon("complete"), build_index.status_icon("APPROVED")
        )

    def test_lifecycle_and_legacy_icons_are_unique(self):
        icons = list(build_index.STATUS_ICONS.values())
        self.assertEqual(len(icons), len(set(icons)))
        self.assertNotIn(build_index.UNKNOWN_STATUS_ICON, icons)

    def test_status_matching_is_case_sensitive(self):
        for status in ["Approved", "approved", "review", "Complete", "WIP"]:
            with self.subTest(status=status):
                errors = build_index.validate(valid_meta(status=status))
                self.assertTrue(any("unknown status" in e for e in errors), errors)

    def test_unknown_status_rejected(self):
        for status in ["active", "done", "[허용된 status 중 택 1]", "draft | wip | complete"]:
            with self.subTest(status=status):
                errors = build_index.validate(valid_meta(status=status))
                self.assertTrue(any("unknown status" in e for e in errors), errors)

    def test_non_string_status_rejected_without_crash(self):
        for status in [["APPROVED"], {"value": "APPROVED"}, 1, True]:
            with self.subTest(status=status):
                errors = build_index.validate(valid_meta(status=status))
                self.assertTrue(any("unknown status" in e for e in errors), errors)

    def test_unknown_status_renders_unknown_icon(self):
        self.assertEqual(build_index.status_icon("active"), build_index.UNKNOWN_STATUS_ICON)
        self.assertEqual(build_index.status_icon(["APPROVED"]), build_index.UNKNOWN_STATUS_ICON)
        self.assertEqual(build_index.status_icon(None), build_index.UNKNOWN_STATUS_ICON)


class TypeTests(unittest.TestCase):
    def test_data_type_recognized(self):
        self.assertIn("data", build_index.KNOWN_TYPES)
        self.assertEqual(build_index.validate(valid_meta(type="data", status="REVIEW")), [])

    def test_existing_types_still_recognized(self):
        for doc_type in ["system", "template", "mechanic", "lore_world", "lore_char",
                         "lore_faction", "event", "planning", "log"]:
            with self.subTest(type=doc_type):
                self.assertEqual(build_index.validate(valid_meta(type=doc_type)), [])

    def test_unknown_type_rejected(self):
        for doc_type in ["combat_status_effect", "entity_index", "Data", "DATA"]:
            with self.subTest(type=doc_type):
                errors = build_index.validate(valid_meta(type=doc_type))
                self.assertTrue(any("unknown type" in e for e in errors), errors)

    def test_non_string_type_rejected_without_crash(self):
        for doc_type in [["mechanic"], {"kind": "data"}, 3]:
            with self.subTest(type=doc_type):
                errors = build_index.validate(valid_meta(type=doc_type))
                self.assertTrue(any("unknown type" in e for e in errors), errors)


class RequiredFieldTests(unittest.TestCase):
    def test_each_required_field_missing_rejected(self):
        for field in build_index.REQUIRED_FIELDS:
            with self.subTest(field=field):
                meta = valid_meta()
                del meta[field]
                errors = build_index.validate(meta)
                self.assertIn(f"missing required field: '{field}'", errors)

    def test_each_required_field_empty_rejected(self):
        for field in build_index.REQUIRED_FIELDS:
            for empty in (None, ""):
                with self.subTest(field=field, value=empty):
                    errors = build_index.validate(valid_meta(**{field: empty}))
                    self.assertIn(f"missing required field: '{field}'", errors)

    def test_required_fields_unchanged(self):
        # Authority / last_updated enforcement is out of scope for this repair.
        self.assertEqual(
            build_index.REQUIRED_FIELDS, ["id", "title", "type", "status", "summary"]
        )


class FrontmatterParsingTests(TempWikiMixin, unittest.TestCase):
    def test_valid_frontmatter_parsed(self):
        path = self.write("a.md", document(VALID_FRONTMATTER))
        meta, error = build_index.extract_frontmatter(path)
        self.assertIsNone(error)
        self.assertEqual(meta["status"], "APPROVED")

    def test_four_dash_opener_rejected(self):
        # Regression for the MECH_NPC_Stats_System `----` header defect.
        path = self.write("a.md", "-" + document(VALID_FRONTMATTER))
        meta, error = build_index.extract_frontmatter(path)
        self.assertIsNone(meta)
        self.assertIsNotNone(error)

    def test_yaml_syntax_error_detected(self):
        path = self.write("a.md", document("id: MECH_Test\ntitle: [unclosed\n"))
        meta, error = build_index.extract_frontmatter(path)
        self.assertIsNone(meta)
        self.assertTrue(error.startswith("yaml-parse-error"), error)

    def test_missing_frontmatter_detected(self):
        path = self.write("a.md", "# No frontmatter\n")
        self.assertEqual(build_index.extract_frontmatter(path), (None, "no-frontmatter"))

    def test_unclosed_frontmatter_detected(self):
        path = self.write("a.md", "---\nid: MECH_Test\n")
        meta, error = build_index.extract_frontmatter(path)
        self.assertIsNone(meta)
        self.assertTrue(error.startswith("malformed-frontmatter"), error)

    def test_non_mapping_frontmatter_detected(self):
        path = self.write("a.md", document("- just\n- a list\n"))
        self.assertEqual(build_index.extract_frontmatter(path), (None, "frontmatter-not-dict"))


class CollectAndRenderTests(TempWikiMixin, unittest.TestCase):
    def test_collect_reports_only_invalid_files(self):
        self.write("01/good_lifecycle.md", document(VALID_FRONTMATTER))
        self.write("01/good_legacy.md", document(VALID_FRONTMATTER.replace("APPROVED", "complete")))
        self.write("03/good_data.md", document(
            VALID_FRONTMATTER.replace("mechanic", "data").replace("APPROVED", "REVIEW")))
        self.write("01/bad_status.md", document(VALID_FRONTMATTER.replace("APPROVED", "active")))
        self.write("01/bad_yaml.md", "-" + document(VALID_FRONTMATTER))
        self.write("Garbage/ignored.md", "# not scanned\n")

        entries, errors, _ = build_index.collect_entries(self.root)
        flagged = sorted(path.name for path, _ in errors)
        self.assertEqual(flagged, ["bad_status.md", "bad_yaml.md"])
        # Files with validation (not parse) errors stay indexed but marked broken.
        self.assertEqual(len(entries), 4)

    def test_render_uses_distinct_icons(self):
        self.write("01/approved.md", document(VALID_FRONTMATTER))
        self.write("01/complete.md", document(VALID_FRONTMATTER.replace("APPROVED", "complete")))
        self.write("01/odd.md", document(VALID_FRONTMATTER.replace(
            "status: APPROVED", "status: [APPROVED]")))
        entries, _, _ = build_index.collect_entries(self.root)
        output = build_index.render(entries, self.root)
        self.assertIn(f"### {build_index.STATUS_ICONS['APPROVED']} `approved.md`", output)
        self.assertIn(f"### {build_index.STATUS_ICONS['complete']} `complete.md`", output)
        self.assertIn(f"### {build_index.UNKNOWN_STATUS_ICON} `odd.md` ⚠️", output)


if __name__ == "__main__":
    unittest.main()
