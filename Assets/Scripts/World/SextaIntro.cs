using UnityEngine;

// La primera vez que Quote entra a SextaCueva, la transmisión se abre sola.
// Al cerrar el cuadro, se corta y el juego sigue. No vuelve a sonar en esa partida.
public class SextaIntro : MonoBehaviour
{
    const string HeardId = "SextaCueva:radio";

    public Sprite faceQuote;
    public Sprite faceBooster;
    public Sprite faceSue;
    public Sprite faceCurly;

    // Q Quote, B Booster, S Sue, C Curly. Mismo orden que las frases.
    const string Speakers =
        "QBQQBBQBBQ" +
        "BQBBQBBQQB" +
        "QBQSQQSBQB" +
        "QQQBSQSQSQ" +
        "BBQSQCCCCQ" +
        "SBQQQQBQBB" +
        "BBBBBBQBBB" +
        "BQ";

    static readonly string[] Lines =
    {
        "An external message is coming in.",
        "Quote, are you there?",
        "Who's talking to me?",
        "Am I hearing voices in my head?",
        "You're not crazy.",
        "I'm Professor Booster.",
        "I don't remember taking any classes.",
        "It seems your memory was wiped on its own.",
        "They must have shot you down.",
        "Do we know each other?",
        "We're allies.",
        "Why am I in this place?",
        "I'll fill you in later.",
        "Right now, tell me where Toroko is.",
        "Toroko?",
        "She's a Mimiga in a green sweater.",
        "Sue's adoptive sister.",
        "Buddy, my memory is blank.",
        "But I saw a lunchbox with legs looking for some Sue.",
        "You must mean Balrog.",
        "That's what the rabbit called him.",
        "Mimiga.",
        "That thing.",
        "Wait, Balrog found Toroko?!",
        "Another voice for my schizophrenia.",
        "Maybe the Polar Star will fix me.",
        "Idiot. I'm not playing around.",
        "Quote, you're saying a Mimiga was with Balrog?",
        "...",
        "YOU are Quote.",
        "Now you tell me.",
        "Yes. The soap with feet kidnapped the rabbit.",
        "I beat him up, but he got away.",
        "Then you can defeat Balrog.",
        "Quote, you have to go save Toroko.",
        "No.",
        "Please. Only you can help her.",
        "I'm nobody's babysitter.",
        "Quote, you're our friend.",
        "I don't remember that.",
        "You're a soldier from the surface.",
        "If anyone can save Toroko, it's you.",
        "Uh-huh. And why would I?",
        "Tira Paro bro",
        "sybau l'll nigga",
        "Quote, please. I need you to find Toroko and save her.",
        "With her silver locket, we can find both of you.",
        "If you don't find her, I won't be able to find you.",
        "I can't detect where you are.",
        "Curly?",
        "He recognized her?",
        "They're a couple. They recognize each other by a code.",
        "Damn. If you're with them, I can trust them.",
        "I guess.",
        "Fine. I'll go get the rabbit.",
        "Old man, give me directions.",
        "Where are you?",
        "There's a giant egg with two zeros.",
        "The Egg Corridor...",
        "Leave through the next door in this room.",
        "You'll enter a long corridor.",
        "Head all the way to the end.",
        "You'll find a key along the way.",
        "Use it to open the door to the Bushlands.",
        "At the end of the Bushlands is the old generator room.",
        "Balrog should be there. It's his hideout.",
        "He must have Toroko there.",
        "Understood.",
        "I don't know where the generator key is.",
        "You'll have to find it.",
        "Good luck, friend.",
        "Yeah, i guess old nigga."
    };

    void Start()
    {
        if (SaveSlots.IsTaken(HeardId))
            return;

        Player.Hold();
        Sprite[] faces = Faces();
        DialogueBox box = DialogueBox.FindBox();
        if (box == null || !box.Show(Lines, Done, null, null, faces))
            Player.Release();
    }

    void Done()
    {
        SaveSlots.MarkTaken(HeardId);
        Player.Release();
    }

    Sprite[] Faces()
    {
        Sprite[] faces = new Sprite[Lines.Length];
        int count = Mathf.Min(Lines.Length, Speakers.Length);
        for (int i = 0; i < count; i++)
        {
            switch (Speakers[i])
            {
                case 'B': faces[i] = faceBooster; break;
                case 'S': faces[i] = faceSue; break;
                case 'C': faces[i] = faceCurly; break;
                default: faces[i] = faceQuote; break;
            }
        }
        return faces;
    }
}
