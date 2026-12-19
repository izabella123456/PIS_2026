ПРОЕКТ: ResettlementRoadmap
Тема: Постановка на учёт по программе переселения

АРХИТЕКТУРА
RoadmapController имеет только одну зависимость — RoadmapCollection.
RoadmapCollection содержит:
- StatusCollection
- PurposeCollection
- CitizenshipCollection
- ForeignCitizenCollection
- RuleCollection

Классы предметной области:
- Status
- Purpose
- Citizenship
- ForeignCitizen
- Rule
- Organization

ЗАПУСК
1. Откройте ResettlementRoadmap.sln в Visual Studio.
2. Используйте .NET Framework 4.8.
3. Запустите проект сочетанием Ctrl+F5.

ПРОГРАММА
Запрашивает гражданство, статус, цель прибытия, даты въезда и прибытия,
количество членов семьи, затем формирует учебную дорожную карту.

Примечание:
Это учебная модель. Расчёт рабочих дней учитывает субботы и воскресенья,
но не учитывает официальные праздничные дни. Перед практическим применением
сроки и адрес подразделения необходимо уточнять по актуальным официальным
источникам.
