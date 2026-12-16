import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PostData {
  id: number;
  userId: number;
  title: string;
  body: string;
}

@Injectable({
  providedIn: 'root'
})
export class Post {

  private http = inject(HttpClient);

  private apiUrl = 'https://jsonplaceholder.typicode.com/posts';

  getPosts(): Observable<PostData[]> {
    return this.http.get<PostData[]>(this.apiUrl);
  }

  getPostById(id: number): Observable<PostData> {
    return this.http.get<PostData>(`${this.apiUrl}/${id}`);
  }

  createPost(title: string, body: string): Observable<PostData> {
    return this.http.post<PostData>(this.apiUrl, {
      title,
      body,
      userId: 1
    });
  }

  updatePost(id: number, title: string, body: string): Observable<PostData> {
    return this.http.patch<PostData>(`${this.apiUrl}/${id}`, {
      title,
      body
    });
  }

  deletePost(id: number): Observable<unknown> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}