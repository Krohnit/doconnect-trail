import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Answer {
  answerId: number;
  questionId: number;
  userId: number;
  username: string;
  content: string;
  status: string;
  createdDate: string;
  approvedDate?: string;
  likeCount: number;
  imagePaths: string[];
  isLikedByCurrentUser: boolean;
  questionTitle?: string;
}

export interface CreateAnswer {
  questionId: number;
  content: string;
  images?: File[];
}

@Injectable({
  providedIn: 'root'
})
export class AnswerService {
  private baseURL = "http://localhost:5122/api";

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  getAnswersByQuestion(questionId: number): Observable<Answer[]> {
    return this.http.get<Answer[]>(`${this.baseURL}/Answer/question/${questionId}`);
  }

  getAnswer(id: number): Observable<Answer> {
    return this.http.get<Answer>(`${this.baseURL}/Answer/${id}`);
  }

  createAnswer(answer: CreateAnswer): Observable<Answer> {
    const formData = new FormData();
    formData.append('questionId', answer.questionId.toString());
    formData.append('content', answer.content);
    
    if (answer.images) {
      answer.images.forEach(image => {
        formData.append('images', image);
      });
    }

    return this.http.post<Answer>(`${this.baseURL}/Answer`, formData, {
      headers: this.getHeaders()
    });
  }

  likeAnswer(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Answer/${id}/like`, {}, {
      headers: this.getHeaders()
    });
  }
}