import { Injectable } from '@angular/core';

export interface CourseData {
  id: number;
  name: string;
  category: string;
  duration: number;
  fee: number;
}

@Injectable({
  providedIn: 'root'
})
export class Course {

  courses: CourseData[] = [
    {
      id: 101,
      name: 'Angular Fundamentals',
      category: 'Development',
      duration: 40,
      fee: 5000
    },
    {
      id: 102,
      name: 'Azure Fundamentals',
      category: 'Cloud',
      duration: 24,
      fee: 4000
    },
    {
      id: 103,
      name: 'Python Programming',
      category: 'Development',
      duration: 30,
      fee: 3500
    },
    {
      id: 104,
      name: 'AWS Fundamentals',
      category: 'Cloud',
      duration: 25,
      fee: 4500
    },
    {
      id: 105,
      name: 'SQL Fundamentals',
      category: 'Database',
      duration: 20,
      fee: 3000
    },
    {
      id: 106,
      name: 'MongoDB',
      category: 'Database',
      duration: 15,
      fee: 2500
    }
  ];

  getCourses() {
    return this.courses;
  }

  getCourseById(id: number) {
    return this.courses.find(course => course.id === id);
  }

  getCoursesByCategory(category: string) {
    if (category === 'All') {
      return this.courses;
    }

    return this.courses.filter(
      course => course.category === category
    );
  }
}