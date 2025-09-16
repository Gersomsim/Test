import { Component, inject, OnInit, signal } from '@angular/core';
import { APIService } from '../../shared/services/api.sevice';
import { Test } from '../../shared/interfaces/test.inteface';
import { rxResource } from "@angular/core/rxjs-interop";
import { APIResponse } from '../../shared/interfaces/api-response.interface';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-test-page',
  imports: [CommonModule],
  templateUrl: './test-page.html',
  styleUrl: './test-page.css'
})
export class TestPage implements OnInit {
  private apiService = inject(APIService)
  test$ = signal<APIResponse<Test> | null>(null)

  ngOnInit() {
    this.apiService.test().subscribe({
      next: (res) => {
        this.test$.set(res)
      },
      error: (err) => {
        console.error('Error al obtener el test:', err);
      }
    })
    
  }
}
