using UnityEditor;
using UnityEngine;

namespace Dream.Mining
{
    public class MiningLab : EditorWindow
    {
        Miner miner = new Miner();
        Vein[] veins = { new Vein(42, 1), new Vein(42, 2) };
        long swing;
        bool debug;
        string feedback = "Click the pale seam to mine.";
        Vector2 scroll;

        [MenuItem("Dream/Mining Lab")]
        static void Open() => GetWindow<MiningLab>("Mining Lab");

        void OnGUI()
        {
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("Starter cave", EditorStyles.boldLabel);
            GUILayout.Label(feedback);
            foreach (var vein in veins)
            {
                var face = GUILayoutUtility.GetRect(100, 90, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(face, new Color(.12f, .16f, .2f));
                if (vein.Depleted)
                {
                    GUI.Label(face, "Mined");
                    continue;
                }
                float x = face.x + face.width * (float)vein.Target;
                float glow = (float)miner.Glow;
                for (int i = 6; i > 0; i--)
                {
                    float radius = face.width * .022f * i;
                    EditorGUI.DrawRect(new Rect(x-radius, face.y, radius*2, face.height),
                        new Color(.3f, .9f, 1, glow * .24f));
                }
                EditorGUI.DrawRect(new Rect(x-3, face.y+10, 6, face.height-20), Color.white);
                var e = Event.current;
                if (e.type == EventType.MouseDown && e.button == 0 && face.Contains(e.mousePosition))
                {
                    bool hit = vein.Strike(miner, vein.Outing, ++swing, true, (e.mousePosition.x-face.x)/face.width);
                    feedback = vein.Depleted ? "Iron collected" : hit ? "Stone cracking" : "Miss";
                    e.Use();
                    Repaint();
                }
                GUILayout.Space(8);
            }
            int total = 0;
            foreach (var batch in miner.Inventory) total += batch.Quantity;
            GUILayout.Label($"Iron × {total}    Mining {miner.Level}    Gathering {miner.Gathering}    SP {miner.GlobalSP}");
            if (GUILayout.Button("Return to town and start next outing"))
                foreach (var v in veins) v.ReturnToTown(v.Outing + 1);
            debug = GUILayout.Toggle(debug, "Debug and tuning");
            if (debug)
            {
                miner.Tuned = GUILayout.Toggle(miner.Tuned, "Smithy tune-up");
                miner.Perception = EditorGUILayout.IntSlider("Perception", (int)miner.Perception, 0, 30);
                GUILayout.Label($"XP {miner.XP}   glow {miner.Glow:R}   mastery {miner.PreciseExtraction}");
                foreach (var v in veins)
                    GUILayout.Label($"Site {v.Site} target {v.Target:R} work {v.Work:R}");
                if (miner.Inventory.Count > 0)
                {
                    var b = miner.Inventory[miner.Inventory.Count-1];
                    GUILayout.Label($"Site {b.Site} accuracy {b.Accuracy:R} tool {b.ToolBonus:R} attribute {b.AttributeBonus:R}\nQuality {b.Quality}\nPurity {b.Purity}", EditorStyles.wordWrappedLabel);
                }
            }
            GUILayout.EndScrollView();
        }
    }
}
