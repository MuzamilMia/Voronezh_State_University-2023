using System.Collections.Generic;

namespace Space_S_True
{
    // Отвечает ТОЛЬКО за хранение и управление структурой экипажа.
    public class SpaceStation
    {
        private readonly List<CrewMember> _crew = new List<CrewMember>();

        public void AddCrewMember(CrewMember member)
        {
            _crew.Add(member);
        }

        public IReadOnlyList<CrewMember> GetCrew()
        {
            return _crew.AsReadOnly();
        }
    }
}
