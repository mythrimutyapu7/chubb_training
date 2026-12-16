import { Component } from '@angular/core';
import { PostManagement } from './post-management/post-management';
import { UserSearch } from './user-search/user-search';

@Component({
  selector: 'app-root',
  imports: [UserSearch],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}