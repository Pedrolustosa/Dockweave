export interface UserAddress {
  postalCode: string;
  street: string;
  number: string;
  complement: string | null;
  neighborhood: string;
  city: string;
  state: string;
  country: string;
  ibgeStateCode: string | null;
  ibgeMunicipalityCode: string | null;
  latitude: number | null;
  longitude: number | null;
}
