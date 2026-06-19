namespace EmployeeApi.Models;

// INHERITANCE + POLYMORPHISM: Manager IS-A Employee with different behavior
// JS: class Manager extends Employee { }
public class Manager : Employee
{
    // Only Manager has this property
    public int TeamSize { get; set; }

    // POLYMORPHISM: same method name, different result per type
    public override string GetRole() => "Manager";

    // Manager bonus = 20% salary + ₹5000 per team member
    // Employee=10%, Developer=15%, Manager=20%+team — same call, different result!
    public override decimal CalculateBonus()
        => (Salary * 0.20m) + (TeamSize * 5000m);
}
