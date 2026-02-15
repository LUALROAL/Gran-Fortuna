// src/app/models/api-response.model.ts
export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string;
}
