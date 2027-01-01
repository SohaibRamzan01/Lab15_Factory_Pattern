# Lab 15 - Factory Design Pattern

Factory pattern in C#: `NotificationFactory.Create()` returns an Email or SMS notification depending on the user's choice.

## Features
- Client code depends only on the `INotification` interface
- Object creation is kept in one place
- Invalid menu choices are handled

## Running
Requires the .NET 8 SDK.

```powershell
dotnet run
```

## Output
```text
1. Email
2. SMS
Select Notification: 1
Email: Welcome to our system!
```

## Diagrams

### Class Diagram
![Class Diagram](docs/diagrams/lab15_class.png)

### Sequence Diagram
![Sequence Diagram](docs/diagrams/lab15_sequence.png)

## Lab Manual
The manual for Labs 11 to 16 is in [docs/Labs_11_to_16_Lab_Manual.docx](docs/Labs_11_to_16_Lab_Manual.docx).

| Lab | Repository |
|---|---|
| Lab 11 | https://github.com/SohaibRamzan01/Lab11_ShoppingCart_ER_Diagram |
| Lab 12 | https://github.com/SohaibRamzan01/Lab12_ShoppingCart_Class_Diagram |
| Lab 13 | https://github.com/SohaibRamzan01/Lab13_Singleton_Pattern |
| Lab 14 | https://github.com/SohaibRamzan01/Lab14_Facade_Pattern |
| Lab 15 | https://github.com/SohaibRamzan01/Lab15_Factory_Pattern |
| Lab 16 | https://github.com/SohaibRamzan01/Lab16_Observer_Pattern |
