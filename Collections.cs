using System;
using System.Collections.Generic;

namespace ResettlementRoadmap
{
    // Коллекции, показанные на диаграмме классов.

    public class StatusCollection
    {
        private readonly List<Status> _items = new List<Status>
        {
            new Status("Участник программы переселения"),
            new Status("Член семьи участника программы переселения"),
            new Status("Иной статус")
        };

        public List<Status> GetStatus()
        {
            return new List<Status>(_items);
        }
    }

    public class PurposeCollection
    {
        private readonly List<Purpose> _items = new List<Purpose>
        {
            new Purpose("Участие в программе переселения"),
            new Purpose("Работа"),
            new Purpose("Обучение"),
            new Purpose("Личное посещение")
        };

        public List<Purpose> GetPurpose()
        {
            return new List<Purpose>(_items);
        }
    }

    public class CitizenshipCollection
    {
        private readonly List<Citizenship> _items = new List<Citizenship>
        {
            new Citizenship("Украина"),
            new Citizenship("Казахстан"),
            new Citizenship("Армения"),
            new Citizenship("Беларусь"),
            new Citizenship("Молдова"),
            new Citizenship("Другое государство")
        };

        public List<Citizenship> GetCitizenship()
        {
            return new List<Citizenship>(_items);
        }
    }

    public class ForeignCitizenCollection
    {
        private readonly List<ForeignCitizen> _items = new List<ForeignCitizen>();

        public ForeignCitizen CreateCitizen(
            Citizenship citizenship,
            Status status,
            DateTime entryDate,
            DateTime arrivalDate,
            Purpose purpose,
            int familyMembersCount)
        {
            ForeignCitizen citizen = new ForeignCitizen(
                citizenship, status, entryDate, arrivalDate, purpose, familyMembersCount);

            Add(citizen);
            return citizen;
        }

        public void Add(ForeignCitizen citizen)
        {
            if (citizen == null)
                throw new ArgumentNullException("citizen");

            _items.Add(citizen);
        }

        public List<ForeignCitizen> GetAll()
        {
            return new List<ForeignCitizen>(_items);
        }
    }

    public class RuleCollection
    {
        private readonly List<Rule> _items;

        public RuleCollection()
        {
            Organization organization = new Organization(
                "Управление по вопросам миграции МВД России",
                "Адрес территориального подразделения уточняется по месту проживания.");

            _items = new List<Rule>
            {
                new Rule(
                    "Заявитель относится к участникам Государственной программы переселения " +
                    "соотечественников или членам их семей.",
                    10,
                    new Purpose("Участие в программе переселения"),
                    organization),

                new Rule(
                    "По указанной цели прибытия порядок программы переселения " +
                    "в рамках данной учебной модели не применяется.",
                    0,
                    new Purpose("Иная цель прибытия"),
                    organization)
            };
        }

        public Rule FindRule(ForeignCitizen citizen)
        {
            if (citizen == null)
                return null;

            string statusName = citizen.Status.Name;
            string purposeName = citizen.Purpose.Name;

            bool eligibleStatus =
                statusName.IndexOf("участник программы переселения",
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                statusName.IndexOf("член семьи участника",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            bool resettlementPurpose =
                purposeName.IndexOf("программе переселения",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            if (eligibleStatus && resettlementPurpose)
                return _items[0];

            return _items[1];
        }

        public string ExecuteRule(ForeignCitizen citizen)
        {
            Rule rule = FindRule(citizen);

            if (rule == null)
                return "Не удалось определить правило для введённых данных.";

            if (rule.Days == 0)
            {
                return rule.Message + Environment.NewLine +
                       "Для получения подходящей информации обратитесь в территориальное " +
                       "подразделение МВД России.";
            }

            DateTime documentDeadline = AddWorkingDays(citizen.ArrivalDate, 5);
            DateTime visitDeadline = AddWorkingDays(citizen.ArrivalDate, rule.Days);

            string documentStatus = GetDeadlineStatus(documentDeadline);
            string visitStatus = GetDeadlineStatus(visitDeadline);

            return
                "ПЕРСОНАЛЬНАЯ ДОРОЖНАЯ КАРТА" + Environment.NewLine +
                "----------------------------------------" + Environment.NewLine +
                "Гражданство: " + citizen.Citizenship.CountryName + Environment.NewLine +
                "Юридический статус: " + citizen.Status.Name + Environment.NewLine +
                "Цель прибытия: " + citizen.Purpose.Name + Environment.NewLine +
                "Дата въезда в РФ: " + citizen.EntryDate.ToString("dd.MM.yyyy") + Environment.NewLine +
                "Дата прибытия к месту проживания: " + citizen.ArrivalDate.ToString("dd.MM.yyyy") + Environment.NewLine +
                "Количество членов семьи: " + citizen.FamilyMembersCount + Environment.NewLine +
                Environment.NewLine +
                "1. Подготовка документов" + Environment.NewLine +
                "Срок: 5 рабочих дней со дня прибытия." + Environment.NewLine +
                "Предельная дата: " + documentDeadline.ToString("dd.MM.yyyy") + Environment.NewLine +
                "Состояние: " + documentStatus + Environment.NewLine +
                Environment.NewLine +
                "2. Личная явка в уполномоченный орган" + Environment.NewLine +
                "Срок: " + rule.Days + " рабочих дней со дня прибытия." + Environment.NewLine +
                "Предельная дата: " + visitDeadline.ToString("dd.MM.yyyy") + Environment.NewLine +
                "Состояние: " + visitStatus + Environment.NewLine +
                Environment.NewLine +
                "Организация: " + rule.Organization.Name + Environment.NewLine +
                "Адрес: " + rule.Organization.Address + Environment.NewLine +
                Environment.NewLine +
                rule.Message;
        }

        private static DateTime AddWorkingDays(DateTime startDate, int days)
        {
            DateTime result = startDate.Date;
            int added = 0;

            while (added < days)
            {
                result = result.AddDays(1);

                if (result.DayOfWeek != DayOfWeek.Saturday &&
                    result.DayOfWeek != DayOfWeek.Sunday)
                {
                    added++;
                }
            }

            return result;
        }

        private static string GetDeadlineStatus(DateTime deadline)
        {
            if (DateTime.Today > deadline.Date)
                return "Срок истёк.";

            if (DateTime.Today == deadline.Date)
                return "Последний день срока — сегодня.";

            return "Срок ещё не истёк.";
        }
    }

    public class RoadmapCollection
    {
        // Все коллекции находятся на уровне RoadmapCollection.
        // RoadmapController не обращается к ним напрямую.
        private readonly StatusCollection _statuses;
        private readonly PurposeCollection _purposes;
        private readonly CitizenshipCollection _citizenships;
        private readonly ForeignCitizenCollection _citizens;
        private readonly RuleCollection _rules;

        public RoadmapCollection()
        {
            _statuses = new StatusCollection();
            _purposes = new PurposeCollection();
            _citizenships = new CitizenshipCollection();
            _citizens = new ForeignCitizenCollection();
            _rules = new RuleCollection();
        }

        public List<Status> GetStatus()
        {
            return _statuses.GetStatus();
        }

        public List<Purpose> GetPurpose()
        {
            return _purposes.GetPurpose();
        }

        public List<Citizenship> GetCitizenship()
        {
            return _citizenships.GetCitizenship();
        }

        public string GetMessage(
            Citizenship citizenship,
            Status status,
            DateTime entryDate,
            DateTime arrivalDate,
            Purpose purpose,
            int familyMembersCount)
        {
            ForeignCitizen citizen = _citizens.CreateCitizen(
                citizenship, status, entryDate, arrivalDate, purpose, familyMembersCount);

            return _rules.ExecuteRule(citizen);
        }
    }
}
