import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Question } from './question-service';
import { Answer } from './answer-service';

export interface DashboardStats {
  totalQuestions: number;
  pendingQuestions: number;
  approvedQuestions: number;
  rejectedQuestions: number;
  totalAnswers: number;
  pendingAnswers: number;
  approvedAnswers: number;
  rejectedAnswers: number;
  totalUsers: number;
  activeUsers: number;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private baseURL = "http://localhost:5122/api";

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  getPendingQuestions(): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.baseURL}/Admin/pending-questions`, {
      headers: this.getHeaders()
    });
  }

  getPendingAnswers(): Observable<Answer[]> {
    return this.http.get<Answer[]>(`${this.baseURL}/Admin/pending-answers`, {
      headers: this.getHeaders()
    });
  }

  getRejectedQuestions(): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.baseURL}/Admin/rejected-questions`, {
      headers: this.getHeaders()
    });
  }

  getRejectedAnswers(): Observable<Answer[]> {
    return this.http.get<Answer[]>(`${this.baseURL}/Admin/rejected-answers`, {
      headers: this.getHeaders()
    });
  }

  approveQuestion(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Admin/approve-question/${id}`, {}, {
      headers: this.getHeaders()
    });
  }

  rejectQuestion(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Admin/reject-question/${id}`, {}, {
      headers: this.getHeaders()
    });
  }

  approveAnswer(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Admin/approve-answer/${id}`, {}, {
      headers: this.getHeaders()
    });
  }

  rejectAnswer(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Admin/reject-answer/${id}`, {}, {
      headers: this.getHeaders()
    });
  }

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.baseURL}/Admin/dashboard-stats`, {
      headers: this.getHeaders()
    });
  }
}
