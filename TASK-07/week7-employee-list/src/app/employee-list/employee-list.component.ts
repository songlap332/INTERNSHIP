import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Employee } from '../models/employee';

@Component({
  selector: 'app-employee-list',
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.css'
})
export class EmployeeListComponent {
  searchText = '';
  selected: Employee | null = null;

  // Sample data. In Week 8 this comes from your Web API.
  employees: Employee[] = [
    { id: 1, name: 'Rahim Uddin', email: 'rahim@example.com', department: 'IT', salary: 45000, isActive: true },
    { id: 2, name: 'Karima Akter', email: 'karima@example.com', department: 'HR', salary: 38000, isActive: true },
    { id: 3, name: 'Sabbir Hasan', email: 'sabbir@example.com', department: 'Accounts', salary: 42000, isActive: false },
    { id: 4, name: 'Nusrat Jahan', email: 'nusrat@example.com', department: 'IT', salary: 52000, isActive: true }
  ];

  get filteredEmployees(): Employee[] {
    const term = this.searchText.trim().toLowerCase();
    return this.employees.filter(e => e.name.toLowerCase().includes(term));
  }

  select(employee: Employee): void {
    this.selected = employee;
  }
}
