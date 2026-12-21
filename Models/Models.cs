using System;

namespace CRM_FixBro.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Fio { get; set; }
        public string BirthDate { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsActive { get; set; }
    }

    public class ServiceSlot
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string SlotDate { get; set; }
        public string TimeStart { get; set; }
        public string TimeEnd { get; set; }
        public bool IsAvailable { get; set; }
        public decimal Price { get; set; }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Fio { get; set; }
        public string Position { get; set; }
        public decimal RatePerHour { get; set; }
        public decimal RatePerService { get; set; }
        public decimal Bonus { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public bool IsActive { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientFio { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeFio { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public string ScheduledDate { get; set; }
        public string ScheduledTime { get; set; }
        public string ArrivalTime { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string CreatedAt { get; set; }
        public string CompletedAt { get; set; }
    }

    public class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string ExpenseDate { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
    }

    public class Income
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string IncomeDate { get; set; }
        public int? OrderId { get; set; }
        public string Description { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }

    public class Rating
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public int Score { get; set; }
        public string Comment { get; set; }
        public string CreatedAt { get; set; }
        public string ServiceName { get; set; }
        public string OrderDate { get; set; }
    }
}
