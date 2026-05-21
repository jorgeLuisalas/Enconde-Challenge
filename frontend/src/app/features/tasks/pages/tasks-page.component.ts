import { DatePipe, NgClass, NgFor, NgIf } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';
import { TaskItem, TaskStatus } from '../models/task-item';
import { TasksService } from '../services/tasks.service';

@Component({
  selector: 'app-tasks-page',
  standalone: true,
  imports: [DatePipe, NgClass, NgFor, NgIf, ReactiveFormsModule],
  templateUrl: './tasks-page.component.html',
  styleUrl: './tasks-page.component.css'
})
export class TasksPageComponent implements OnInit {
  tasks: TaskItem[] = [];
  loading = false;
  saving = false;
  errorMessage = '';

  taskForm = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(160)]],
    description: ['', [Validators.maxLength(1000)]]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly tasksService: TasksService,
    private readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.loading = true;
    this.errorMessage = '';

    this.tasksService.getTasks()
      .pipe(finalize(() => this.loading = false))
      .subscribe({
        next: tasks => this.tasks = tasks,
        error: error => this.errorMessage = this.getError(error)
      });
  }

  createTask(): void {
    if (this.taskForm.invalid) {
      this.taskForm.markAllAsTouched();
      return;
    }

    this.saving = true;
    this.errorMessage = '';

    this.tasksService.createTask(this.taskForm.getRawValue())
      .pipe(finalize(() => this.saving = false))
      .subscribe({
        next: task => {
          this.tasks = [task, ...this.tasks];
          this.taskForm.reset();
        },
        error: error => this.errorMessage = this.getError(error)
      });
  }

  advanceStatus(task: TaskItem): void {
    const nextStatus = this.getNextStatus(task.status);
    if (!nextStatus) {
      return;
    }

    this.tasksService.changeStatus(task.id, nextStatus)
      .subscribe({
        next: updatedTask => this.tasks = this.tasks.map(item => item.id === updatedTask.id ? updatedTask : item),
        error: error => this.errorMessage = this.getError(error)
      });
  }

  deleteTask(task: TaskItem): void {
    if (!task.canDelete || !confirm(`¿Eliminar "${task.title}"?`)) {
      return;
    }

    this.tasksService.deleteTask(task.id)
      .subscribe({
        next: () => this.tasks = this.tasks.filter(item => item.id !== task.id),
        error: error => this.errorMessage = this.getError(error)
      });
  }

  logout(): void {
    this.auth.logout();
  }

  getNextStatus(status: TaskStatus): TaskStatus | null {
    if (status === 'Pending') {
      return 'InProgress';
    }

    if (status === 'InProgress') {
      return 'Done';
    }

    return null;
  }

  getStatusLabel(status: TaskStatus): string {
    return status === 'InProgress' ? 'In Progress' : status;
  }

  getStatusClass(status: TaskStatus): string {
    return {
      Pending: 'text-bg-secondary',
      InProgress: 'text-bg-warning',
      Done: 'text-bg-success'
    }[status];
  }

  private getError(error: unknown): string {
    const apiError = error as { error?: { detail?: string; message?: string } };
    return apiError.error?.detail || apiError.error?.message || 'Ocurrió un error. Probá de nuevo.';
  }
}
