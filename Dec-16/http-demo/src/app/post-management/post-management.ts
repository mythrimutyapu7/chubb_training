import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Post, PostData } from '../post';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-post-management',
  imports: [FormsModule],
  templateUrl: './post-management.html',
  styleUrl: './post-management.css'
})
export class PostManagement {

  private postService = inject(Post);

  posts = signal<PostData[]>([]);
  selectedPost = signal<PostData | null>(null);
  message = signal('');
  error = signal('');
  loading = signal(false);

  postId: number | null = null;
  title = '';
  body = '';

  resetMessages() {
    this.message.set('');
    this.error.set('');
    this.selectedPost.set(null);
  }

  handleError(err: HttpErrorResponse) {
    this.loading.set(false);

    if (err.status === 404) {
      this.error.set('Invalid post ID. Post not found.');
    } else {
      this.error.set('Something went wrong. Please try again.');
    }
  }

  validId(): boolean {
    if (
      this.postId === null ||
      !Number.isInteger(this.postId) ||
      this.postId < 1 ||
      this.postId > 100
    ) {
      this.error.set('Please enter a valid post ID (1-100).');
      return false;
    }

    return true;
  }

  validForm(): boolean {
    if (!this.title.trim() || !this.body.trim()) {
      this.error.set('Title and body are required.');
      return false;
    }

    return true;
  }

  // Retrieve all posts
  getAllPosts() {
    this.resetMessages();
    this.loading.set(true);

    this.postService.getPosts().subscribe({
      next: (data) => {
        this.posts.set(data);
        this.message.set('All posts retrieved successfully.');
        this.loading.set(false);
      },
      error: (err) => this.handleError(err)
    });
  }

  // Retrieve post by ID
  getPostById() {
    this.resetMessages();

    if (!this.validId()) return;

    this.loading.set(true);

    this.postService.getPostById(this.postId!).subscribe({
      next: (data) => {
        this.selectedPost.set(data);
        this.title = data.title;
        this.body = data.body;
        this.message.set('Post retrieved successfully.');
        this.loading.set(false);
      },
      error: (err) => this.handleError(err)
    });
  }

  // Create a new post
  createPost() {
    this.resetMessages();

    if (!this.validForm()) return;

    this.loading.set(true);

    this.postService.createPost(this.title, this.body).subscribe({
      next: (data) => {
        this.selectedPost.set(data);
        this.posts.update(posts => [
          data,
          ...posts.filter(post => post.id !== data.id)
        ]);
        this.message.set('Post created successfully.');
        this.loading.set(false);
        this.clearForm();
      },
      error: (err) => this.handleError(err)
    });
  }

  // Update an existing post
  updatePost() {
    this.resetMessages();

    if (!this.validId() || !this.validForm()) return;

    this.loading.set(true);

    this.postService.updatePost(
      this.postId!,
      this.title,
      this.body
    ).subscribe({
      next: (data) => {
        this.selectedPost.set(data);

        this.posts.update(posts =>
          posts.map(post => post.id === data.id ? data : post)
        );

        this.message.set('Post updated successfully.');
        this.loading.set(false);
        this.clearForm();
      },
      error: (err) => this.handleError(err)
    });
  }

  // Delete a post
  deletePost() {
    this.resetMessages();

    if (!this.validId()) return;

    const id = this.postId!;
    this.loading.set(true);

    this.postService.deletePost(id).subscribe({
      next: () => {
        this.posts.update(posts =>
          posts.filter(post => post.id !== id)
        );

        this.message.set('Post deleted successfully.');
        this.loading.set(false);
        this.clearForm();
      },
      error: (err) => this.handleError(err)
    });
  }

  clearForm() {
    this.postId = null;
    this.title = '';
    this.body = '';
  }
}