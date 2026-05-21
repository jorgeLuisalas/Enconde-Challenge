export type TaskStatus = 'Pending' | 'InProgress' | 'Done';

export interface TaskItem {
  id: string;
  title: string;
  description?: string | null;
  status: TaskStatus;
  createdByUserId: string;
  createdByName: string;
  createdAtUtc: string;
  canDelete: boolean;
}

export interface CreateTaskRequest {
  title: string;
  description?: string | null;
}

export interface ChangeTaskStatusRequest {
  status: TaskStatus;
}
