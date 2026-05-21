import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ChangeTaskStatusRequest, CreateTaskRequest, TaskItem, TaskStatus } from '../models/task-item';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private readonly apiUrl = `${environment.apiUrl}/tasks`;

  constructor(private readonly http: HttpClient) {}

  getTasks(): Observable<TaskItem[]> {
    return this.http.get<TaskItem[]>(this.apiUrl);
  }

  createTask(request: CreateTaskRequest): Observable<TaskItem> {
    return this.http.post<TaskItem>(this.apiUrl, request);
  }

  changeStatus(taskId: string, status: TaskStatus): Observable<TaskItem> {
    const request: ChangeTaskStatusRequest = { status };
    return this.http.put<TaskItem>(`${this.apiUrl}/${taskId}/status`, request);
  }

  deleteTask(taskId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${taskId}`);
  }
}
