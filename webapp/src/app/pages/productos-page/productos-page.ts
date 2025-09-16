import { Component, computed, inject, signal } from '@angular/core';
import { APIResponse } from '../../shared/interfaces/api-response.interface';
import { Producto } from '../../shared/interfaces/producto.interface';
import { APIService } from '../../shared/services/api.sevice';
import { JsonPipe } from '@angular/common';


@Component({
  selector: 'app-productos-page',
  imports: [JsonPipe],
  templateUrl: './productos-page.html',
})
export class ProductosPage {
  private apiService = inject(APIService);
  
  response = signal<APIResponse<Producto[]> | null>(null);
  productos = computed(() => this.response()?.respuesta || []);
  activeTab = signal('resultado');


  ngOnInit() {
    this.apiService.productos()
      .subscribe({
        next: (res) => {
          this.response.set(res)
        },
        error: (err) => {
          console.error('Error al obtener los productos:', err);
        }
      })
  }
  handleClick(tab: string) {
    this.activeTab.set(tab);
  }
}
