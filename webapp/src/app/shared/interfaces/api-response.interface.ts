export interface APIResponse<T> {
  codigo: string;
  mensaje: string;
  folio: string;
  respuesta: T;
}