using System.Collections;

namespace Week10;

public class Party : IEnumerable<Character>
{
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private List<Character> _characters = new List<Character>();

    public void AddCharacter(Character character)
    {
        _characters.Add(character);
    }

    public IEnumerator<Character> GetEnumerator()
    {
        foreach (var character in _characters)
        {
            yield return character;
        }
    }

    public IEnumerable<Character> GetActiveCharacters()
    {
        foreach (var character in _characters)
        {
            if (character.State == "Active")
            {
                yield return character;
            }
        }
    }

    public IEnumerable<Character> GetCharactersByHealth()
    {
        foreach (var character in _characters)
        {
            if (character.Health < 60)
            {
                yield return character;
            }
        }
    }
}