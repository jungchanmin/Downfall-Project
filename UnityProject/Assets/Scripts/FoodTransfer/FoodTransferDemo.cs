using Downfall.Time;
using UnityEngine;

namespace Downfall.FoodTransfer
{
    public sealed class FoodTransferDemo : MonoBehaviour
    {
        private DayCycle cycle;
        private FoodTransferPrototype food;
        private string result = "Ready. Values and survivor are temporary test data.";

        private void Awake()
        {
            cycle = new DayCycle();
            food = new FoodTransferPrototype();
        }

        private void OnGUI()
        {
            var scale = Mathf.Max(1f, Mathf.Min(Screen.width / 1000f, Screen.height / 700f));
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
            GUILayout.BeginArea(new Rect(24, 24, 900, 650));
            GUILayout.Label("FOOD TRANSFER — PROTOTYPE / TEST DATA", GUI.skin.box);
            GUILayout.Space(12);
            GUILayout.Label($"Day {cycle.CurrentDay}   |   Phase: {cycle.CurrentPhase}   |   Survivor: {(food.Away ? "AWAY" : "HIDEOUT")}");
            GUILayout.Label($"Hideout food: {food.Storage}        Personal food: {food.Personal}");
            GUILayout.Space(12);
            if (GUILayout.Button("Supply 2 food (Morning)", GUILayout.Height(42))) result = food.Allocate(cycle.CurrentPhase, 2);
            if (GUILayout.Button("Depart (Noon test)", GUILayout.Height(42))) result = food.Depart(cycle.CurrentPhase);
            if (GUILayout.Button("Find 1 food (Noon test)", GUILayout.Height(42))) result = food.FindFood(cycle.CurrentPhase, 1);
            if (GUILayout.Button("Confirm return (Evening test)", GUILayout.Height(42))) result = food.ConfirmReturn(cycle.CurrentPhase);
            if (GUILayout.Button("Complete phase", GUILayout.Height(42))) result = cycle.CompletePhase() ? "Phase advanced." : "Campaign ended.";
            GUILayout.Space(12);
            GUILayout.Label("Result: " + result, GUI.skin.box);
            GUILayout.EndArea();
        }
    }
}
