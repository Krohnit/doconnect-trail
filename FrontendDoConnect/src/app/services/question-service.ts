import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Question {
  questionId: number;
  userId: number;
  username: string;
  title: string;
  content: string;
  topic: string;
  status: string;
  createdDate: string;
  approvedDate?: string;
  viewCount: number;
  likeCount: number;
  answerCount: number;
  imagePaths: string[];
  isLikedByCurrentUser: boolean;
}

export interface CreateQuestion {
  title: string;
  content: string;
  topic: string;
  images?: File[];
}

@Injectable({
  providedIn: 'root'
})
export class QuestionService {
  private baseURL = "http://localhost:5122/api";

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  getQuestions(topic?: string, search?: string, page: number = 1, pageSize: number = 10): Observable<Question[]> {
    let url = `${this.baseURL}/Question?page=${page}&pageSize=${pageSize}`;
    if (topic) url += `&topic=${encodeURIComponent(topic)}`;
    if (search) url += `&search=${encodeURIComponent(search)}`;
    return this.http.get<Question[]>(url);
  }

  getQuestion(id: number): Observable<Question> {
    return this.http.get<Question>(`${this.baseURL}/Question/${id}`);
  }

  createQuestion(question: CreateQuestion): Observable<Question> {
    const formData = new FormData();
    formData.append('title', question.title);
    formData.append('content', question.content);
    formData.append('topic', question.topic);
    
    if (question.images) {
      question.images.forEach(image => {
        formData.append('images', image);
      });
    }

    return this.http.post<Question>(`${this.baseURL}/Question`, formData, {
      headers: this.getHeaders()
    });
  }

  likeQuestion(id: number): Observable<any> {
    return this.http.post(`${this.baseURL}/Question/${id}/like`, {}, {
      headers: this.getHeaders()
    });
  }

  searchQuestions(query: string, topic?: string, page: number = 1, pageSize: number = 10): Observable<Question[]> {
    let url = `${this.baseURL}/Search/questions?query=${encodeURIComponent(query)}&page=${page}&pageSize=${pageSize}`;
    if (topic) url += `&topic=${encodeURIComponent(topic)}`;
    return this.http.get<Question[]>(url);
  }

  getPopularTopics(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseURL}/Search/topics`);
  }

  getSearchSuggestions(query: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseURL}/Search/suggestions?query=${encodeURIComponent(query)}`);
  }
}