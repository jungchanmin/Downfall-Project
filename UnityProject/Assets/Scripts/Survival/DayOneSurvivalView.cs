using Downfall.Time;
using UnityEngine;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

namespace Downfall.Survival
{
    [RequireComponent(typeof(DayCycleHost))]
    public sealed class DayOneSurvivalView : MonoBehaviour
    {
        private DayCycleHost host;
        private DayOneSurvival survival;
        private int selectedSurvivor;
        private string result = "Select a survivor during Morning to assign food.";

        private void Awake()
        {
            host = GetComponent<DayCycleHost>();
            survival = new DayOneSurvival(host.Cycle, sharedFood: 5, firstHunger: 2, secondHunger: 0);
            LogState();
        }

        private void OnDestroy() => survival?.Dispose();

        private void OnGUI()
        {
            var previousMatrix = GUI.matrix;
            var scale = Mathf.Min(Screen.width / 720f, Screen.height / 550f);
            var position = new Vector3((Screen.width - 720f * scale) / 2f, 0f, 0f);
            GUI.matrix = Matrix4x4.TRS(position, Quaternion.identity, new Vector3(scale, scale, 1f));

            GUILayout.BeginArea(new Rect(24, 24, 672, 502), GUI.skin.box);
            var cycle = host.Cycle;
            GUILayout.Label(cycle.IsCampaignTimeEnded ? "Campaign time ended" : $"Day {cycle.CurrentDay} / {cycle.CurrentPhase}");
            GUILayout.Label($"Hideout food: {survival.SharedFood}");
            GUILayout.Space(12);

            for (var index = 0; index < survival.Survivors.Count; index++)
            {
                var survivor = survival.Survivors[index];
                var location = survivor.IsAway ? "Away on expedition" : "At the hideout";
                var label = $"{survivor.Name}  |  {location}  |  Personal food: {survivor.PersonalFood}";
                if (GUILayout.Toggle(selectedSurvivor == index, label, GUI.skin.button, GUILayout.Height(36)))
                    selectedSurvivor = index;
            }

            GUILayout.Space(12);
            if (!cycle.IsCampaignTimeEnded)
            {
                DrawActions(cycle.CurrentPhase);
                GUILayout.Space(12);
                if (ActionButton("Complete phase"))
                {
                    host.CompletePhase();
                    if (cycle.IsCampaignTimeEnded)
                        result = "Campaign time ended.";
                    else if (cycle.CurrentPhase == DayPhase.Dawn)
                        result = "A new day began. Daily hunger decrease applied.";
                    else
                        result = "Phase completed.";
                    LogState();
                }
            }
            GUILayout.Space(12);
            GUILayout.Label(result, GUI.skin.box);
            GUILayout.EndArea();
            GUI.matrix = previousMatrix;
        }

        private void DrawActions(DayPhase phase)
        {
            switch (phase)
            {
                case DayPhase.Morning:
                    if (ActionButton("Serve 1 meal"))
                        ShowResult(survival.ServeMeal(selectedSurvivor), "Meal served.");
                    DrawSupplyButton();
                    break;
                case DayPhase.Noon:
                    if (ActionButton("Depart (demo)"))
                        ShowResult(survival.Depart(selectedSurvivor), "Expedition started.");
                    DrawSupplyButton();
                    if (ActionButton("Find 1 food (demo)"))
                        ShowResult(survival.FindFood(selectedSurvivor, 1), "Food added to personal supplies.");
                    break;
                case DayPhase.Evening:
                    if (ActionButton("Confirm return (demo)"))
                        ShowResult(survival.ConfirmReturn(selectedSurvivor), "Return confirmed. Food moved to the hideout.");
                    break;
            }
        }

        private void DrawSupplyButton()
        {
            if (ActionButton("Pack 2 expedition food (demo)"))
                ShowResult(survival.SupplyExpedition(selectedSurvivor, 2), "Expedition food packed.");
        }

        private static bool ActionButton(string label) => GUILayout.Button(label, GUILayout.Height(36));

        private void ShowResult(Outcome outcome, string success)
        {
            result = outcome switch
            {
                Outcome.Success => success,
                Outcome.WrongPhase => "This action is unavailable in the current phase.",
                Outcome.AwayFromHideout => "The survivor is away on an expedition.",
                Outcome.AlreadyAtHideout => "The survivor is already at the hideout.",
                Outcome.InsufficientFood => "There is insufficient food in the hideout.",
                Outcome.MealLimitReached => "The survivor has reached today's meal limit.",
                Outcome.FullHungerOutsideDemoScope => "This survivor cannot receive a meal in this demo.",
                _ => "The food quantity could not be applied."
            };
            LogState();
        }

        private void LogState()
        {
            var cycle = host.Cycle;
            Debug.Log($"[Day One] Day {cycle.CurrentDay} / {cycle.CurrentPhase} | {result} " +
                $"Hideout food: {survival.SharedFood} | " +
                $"Personal food A/B: {survival.Survivors[0].PersonalFood}/{survival.Survivors[1].PersonalFood}", this);
        }
    }
}
