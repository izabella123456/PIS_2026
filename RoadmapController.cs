using System;
using System.Collections.Generic;

namespace ResettlementRoadmap
{
    // ВАЖНО: RoadmapController имеет зависимость только от RoadmapCollection.
    public class RoadmapController
    {
        private readonly RoadmapCollection _roadmap;

        public RoadmapController()
        {
            _roadmap = new RoadmapCollection();
        }

        public List<Status> GetStatus()
        {
            return _roadmap.GetStatus();
        }

        public List<Purpose> GetPurpose()
        {
            return _roadmap.GetPurpose();
        }

        public List<Citizenship> GetCitizenship()
        {
            return _roadmap.GetCitizenship();
        }

        public string GetMessage(
            Citizenship citizenship,
            Status status,
            DateTime entryDate,
            DateTime arrivalDate,
            Purpose purpose,
            int familyMembersCount)
        {
            if (citizenship == null)
                throw new ArgumentException("Не выбрано гражданство.");

            if (status == null)
                throw new ArgumentException("Не выбран юридический статус.");

            if (purpose == null)
                throw new ArgumentException("Не выбрана цель прибытия.");

            if (entryDate.Date > DateTime.Today)
                throw new ArgumentException("Дата въезда не может быть в будущем.");

            if (arrivalDate.Date > DateTime.Today)
                throw new ArgumentException("Дата прибытия не может быть в будущем.");

            if (arrivalDate.Date < entryDate.Date)
                throw new ArgumentException("Дата прибытия не может предшествовать дате въезда.");

            if (familyMembersCount < 0)
                throw new ArgumentException("Количество членов семьи не может быть отрицательным.");

            return _roadmap.GetMessage(
                citizenship, status, entryDate, arrivalDate, purpose, familyMembersCount);
        }
    }
}
