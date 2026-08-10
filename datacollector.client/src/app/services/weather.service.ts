import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';
import { WeatherReading } from '../models/weather-reading';

@Injectable({
  providedIn: 'root'
})
export class WeatherService {
  private hubConnection: signalR.HubConnection;
  private readingReceived = new Subject<WeatherReading>();

  public readonly readings$: Observable<WeatherReading> = this.readingReceived.asObservable();

  constructor(private http: HttpClient) {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/weather')
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveWeatherUpdate', (reading: WeatherReading) => {
      this.readingReceived.next(reading);
    });

    this.hubConnection.start().catch(err => console.error('SignalR connection error:', err));
  }

  getCities(): Observable<string[]> {
    return this.http.get<string[]>('/cities');
  }

  getLatest(city: string): Observable<WeatherReading> {
    return this.http.get<WeatherReading>(`/weather/${encodeURIComponent(city)}/latest`);
  }
}
