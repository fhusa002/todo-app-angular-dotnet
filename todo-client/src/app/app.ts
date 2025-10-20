import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { TodoService, TodoItem } from './todo.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App {
  private api = inject(TodoService);
  todoList: TodoItem[] = [];
  newTask = '';

  constructor() {
    this.loadItems();
  }

  loadItems() {
    this.api.getAll().subscribe({
      next: data => (this.todoList = data),
      error: err => console.error('Error loading todos', err)
    });
  }

  addItem() {
    const title = this.newTask.trim();
    if (!title) return;
    this.api.add(title).subscribe({
      next: item => {
        this.todoList.push(item);
        this.newTask = '';
      },
      error: err => console.error('Error adding todo', err)
    });
  }

  deleteItem(id: string) {
    this.api.delete(id).subscribe({
      next: () => (this.todoList = this.todoList.filter(i => i.id !== id)),
      error: err => console.error('Error deleting todo', err)
    });
  }
}
