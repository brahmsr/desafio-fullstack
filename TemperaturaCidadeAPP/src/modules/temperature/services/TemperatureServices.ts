import { api } from '@/shared/services/api';
import type { PaginatesdResponse } from '@/shared/types/pagination';

export interface TemperaturePayload {
    city?: string;
}

export interface TemperaturePayloadByCoordinates {
    latitude: number;
    longitude: number;
}

export interface TemperatureResponse {
    id: string;
    city: string | null;
    latitude: number | null;
    longitude: number | null;
    temperature: number;
    unit: 'Celsius' | 'Fahrenheit' | 'Kelvin';
    recordedAt: string;
}

export enum TemperatureUnit {
  Celsius = 0,
  Fahrenheit = 1,
  Kelvin = 2
}


export const TemperatureService = {
    recordTemperatureByCity(data: TemperaturePayload, unit: TemperatureUnit) {
        return api.post<TemperatureResponse>(`/api/weather/city?unit=${unit}`, data);
    },

    recordTemperatureByLatLong(data: TemperaturePayloadByCoordinates, unit: TemperatureUnit) {
        return api.post<TemperatureResponse>(`/api/weather/coordinates?unit=${unit}`, data);
    },

    getHistoryTemperaturebyCity(city: string, page: number, size: number, unit: TemperatureUnit) {
        return api
        .get<PaginatesdResponse<TemperatureResponse>>
        (`/api/weather/history?city=${city}&page=${page}&pageSize=${size}&unit=${unit}`);
    },

    getHistoryTemperaturebyCoordinates(latitude: number, longitude: number, page: number, size: number, unit: TemperatureUnit) {
        return api.get<PaginatesdResponse<TemperatureResponse>>
        ('/api/weather/history',
            {params: {latitude, longitude, page, pageSize: size, unit} }
        );
    },
    getAllHistoryTemperature(page: number, size: number, unit: TemperatureUnit) {
        return api.get<PaginatesdResponse<TemperatureResponse>>(
            `/api/weather/history?page=${page}&pageSize=${size}&unit=${unit}`
        );
    }
};
