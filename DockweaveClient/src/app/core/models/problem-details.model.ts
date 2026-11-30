export interface ProblemDetails {
  status?: number;
  code?: string;
  title?: string;
  retryAfterSeconds?: number;
  errors?: Record<string, string[]>;
}
