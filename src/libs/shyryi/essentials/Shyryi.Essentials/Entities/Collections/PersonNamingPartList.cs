using Shyryi.Essentials.Enums;
using Shyryi.Essentials.Interfaces.WithName;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Essentials.Utils.WithName;

namespace Shyryi.Essentials.Entities.Collections;

public class PersonNamingPartList :
    BasicIListDecorator<PersonNamingPartList.Item>
{
    public string GetName(IPersonNaming personNaming)
    {
        var displayName = string.Empty;

        if (DecoratedList.Count > 0)
        {
            displayName = DecoratedList[0].GetNamePart(personNaming);
        }

        for (int index = 1; index < DecoratedList.Count; index++)
        {
            var item = DecoratedList[index];

            displayName += $" {item.GetNamePart(personNaming)}";
        }

        return displayName;
    }

    public class Item
    {
        public Item() { }

        public Item(params PersonNamingPart[] candidates)
        {
            Candidates = candidates;
        }

        public PersonNamingPart[] Candidates { get; set; } = Array.Empty<PersonNamingPart>();

        public bool IsInitial { get; set; }

        public Func<IEnumerable<string>, IEnumerable<string>>? Transform { get; set; }

        public Func<IEnumerable<string>, string>? InitialGenerator { get; set; }

        public string GetNamePart(IPersonNaming personNaming)
        {
            var namePart = string.Empty;

            foreach (var candidate in Candidates)
            {
                var candidateValue = personNaming.GetNamingPartValue(candidate);

                if (candidateValue.IsNullOrWhiteSpace()) continue;

                var candidateLetters = candidateValue.Select(character => character.ToString());

                if (Transform is not null) candidateLetters = Transform(candidateLetters);

                if (IsInitial)
                {
                    namePart = InitialGenerator?.Invoke(candidateLetters)
                                              ?? $"{candidateLetters.First()}.";
                }
                else
                {
                    namePart = candidateLetters.Aggregate((current, next) => $"{current}{next}");
                }

                break;
            }

            return namePart;
        }
    }
}
