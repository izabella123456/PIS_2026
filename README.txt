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

ПРОГРАММА
Запрашивает гражданство, статус, цель прибытия, даты въезда и прибытия,
количество членов семьи, затем формирует учебную дорожную карту.
