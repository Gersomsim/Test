import { Component, inject, output } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-form-plazo',
  imports: [ReactiveFormsModule],
  templateUrl: './form-plazo.html',
})
export class FormPlazo {
  fb = inject(FormBuilder);

  form = this.fb.group({
    idCanal: ['', [Validators.required, Validators.min(1)]],
    idPais: ['', [Validators.required, Validators.min(1)]],
    idPeriodo: ['', [Validators.required, Validators.min(1)]],
    codigoTipoCliente: ['', [Validators.required]],
    codigoTipoPromocion: ['', [Validators.required, Validators.min(1)]],
  });

  filters = output<FormGroup['value']>();


  enviar() {
    if (this.form.valid) {
      console.log(this.form.value);
      
      this.filters.emit(this.form.value);
    }else {
      alert('Formulario inválido');
    }
  }

}
