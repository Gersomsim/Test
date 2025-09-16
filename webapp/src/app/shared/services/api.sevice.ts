import { HttpClient } from "@angular/common/http";
import { environment } from "../../../environments/environment.development";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { APIResponse } from "../interfaces/api-response.interface";
import { Producto } from "../interfaces/producto.interface";
import { Plazo } from "../interfaces/plazo.interface";
import { Test } from "../interfaces/test.inteface";

@Injectable({
  providedIn: 'root',
})
export class APIService {
  private baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}


  test(): Observable<APIResponse<Test>> {
    const url = `${this.baseUrl}/test`;
    return this.http.get<APIResponse<Test>>(url);
  }

  productos(): Observable<APIResponse<Producto[]>> {
    const url = `${this.baseUrl}/productos`;
    return this.http.get<APIResponse<Producto[]>>(url);
  }

  plazos(filters: any): Observable<APIResponse<Plazo[]>> {
    const url = `${this.baseUrl}/plazos`;
    return this.http.post<APIResponse<Plazo[]>>(url, filters);
  }

}
