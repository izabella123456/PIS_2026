using System;

namespace ResettlementRoadmap
{
    // Классы предметной области согласно диаграмме классов.

    public class Citizenship
    {
        public string CountryName { get; set; }

        public Citizenship(string countryName)
        {
            CountryName = countryName;
        }

        public override string ToString()
        {
            return CountryName;
        }
    }

    public class Status
    {
        public string Name { get; set; }

        public Status(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class Purpose
    {
        public string Name { get; set; }

        public Purpose(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class ForeignCitizen
    {
        public Citizenship Citizenship { get; set; }
        public Status Status { get; set; }
        public Purpose Purpose { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public int FamilyMembersCount { get; set; }

        public ForeignCitizen(
            Citizenship citizenship,
            Status status,
            DateTime entryDate,
            DateTime arrivalDate,
            Purpose purpose,
            int familyMembersCount)
        {
            Citizenship = citizenship;
            Status = status;
            EntryDate = entryDate.Date;
            ArrivalDate = arrivalDate.Date;
            Purpose = purpose;
            FamilyMembersCount = familyMembersCount;
        }
    }

    public class Organization
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public Organization(string name, string address)
        {
            Name = name;
            Address = address;
        }
    }

    public class Rule
    {
        public string Message { get; set; }
        public int Days { get; set; }
        public Purpose Purpose { get; set; }
        public Organization Organization { get; set; }

        public Rule(string message, int days, Purpose purpose, Organization organization)
        {
            Message = message;
            Days = days;
            Purpose = purpose;
            Organization = organization;
        }
    }
}
