using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections.Generic;
using System.Linq;

[RequireComponent(typeof(SpellExecuter))]
public class VoiceSpellCaster : MonoBehaviour
{
    private KeywordRecognizer recognizer;
    private SpellExecuter spellExecuter;

    private Dictionary<string, Spell> incantationMap;

    private float checkTimer;
    private void Awake()
    {
        spellExecuter = GetComponent<SpellExecuter>();
        incantationMap = new Dictionary<string, Spell>();
    }

    
    void Start()
    {
        foreach (Spell spell in spellExecuter.spells)
        {
            string phrase = IncantationToString(spell.incantation);

            if (!incantationMap.ContainsKey(phrase))
            {
                incantationMap.Add(phrase, spell);
                Debug.Log($"Registered incantation: \"{phrase}\"");
            }
            else
            {
                Debug.LogWarning($"Duplicate incantation: {phrase}");
            }
        }

        recognizer = new KeywordRecognizer(
            incantationMap.Keys.ToArray(),
            ConfidenceLevel.Medium
        );

        recognizer.OnPhraseRecognized += OnPhraseRecognized;
        recognizer.Start();
    }
    void Update()
    {
        checkTimer += Time.deltaTime;

        if (checkTimer > 1.0f) // check every second
        {
            checkTimer = 0f;

            if (recognizer != null && !recognizer.IsRunning)
            {
                Debug.LogWarning("KeywordRecognizer stopped — restarting");
                RestartRecognizer();
            }
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && recognizer != null && !recognizer.IsRunning)
        {
            Debug.Log("App regained focus — restarting recognizer");
            RestartRecognizer();
        }
    }
    void RestartRecognizer()
    {
        try
        {
            recognizer.OnPhraseRecognized -= OnPhraseRecognized;
            recognizer.Stop();
            recognizer.Dispose();
        }
        catch { }

        recognizer = new KeywordRecognizer(
            incantationMap.Keys.ToArray(),
            ConfidenceLevel.Medium
        );

        recognizer.OnPhraseRecognized += OnPhraseRecognized;
        recognizer.Start();
    }


    private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log($"Heard incantation: {args.text}");

        if (incantationMap.TryGetValue(args.text, out Spell spell))
        {
            spellExecuter.ExecuteSpell(spell);
        }
    }

    private string IncantationToString(Spell.KeyWord[] incantation)
    {
        return string.Join(" ",
            incantation
                .Where(k => k != Spell.KeyWord.None)
                .Select(k => k.ToString())
        );
    }

    private void OnDestroy()
    {
        if (recognizer != null)
        {
            recognizer.Stop();
            recognizer.Dispose();
        }
    }
}
