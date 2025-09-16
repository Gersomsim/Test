import { Component, inject, signal } from '@angular/core';
import { FormPlazo } from './components/form-plazo/form-plazo';
import { APIService } from '../../shared/services/api.sevice';
import { Plazo } from '../../shared/interfaces/plazo.interface';

interface Filters {
    "idCanal": number,
    "idPais": number,
    "idPeriodo": number,
    "codigoTipoCliente": string,
    "codigoTipoPromocion": number
}


@Component({
  selector: 'app-plazos-page',
  imports: [FormPlazo],
  templateUrl: './plazos-page.html',
})
export class PlazosPage {
  apiService = inject(APIService)
  plazos = signal<Plazo[]>([])

  onFilters($event: Filters) {
    this.apiService.plazos($event).subscribe({
      next: (resp) => {
        this.plazos.set(resp.respuesta)
      }
    })
  }

}
