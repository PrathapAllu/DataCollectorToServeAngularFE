import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { WeatherService } from './services/weather.service';
import { WeatherReading } from './models/weather-reading';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css'
})
export class App implements OnInit, OnDestroy {
  public latestReading: WeatherReading | null = null;

  private readingSubscription: Subscription | null = null;

  constructor(private weatherService: WeatherService) {}

  ngOnInit() {
    this.readingSubscription = this.weatherService.readings$
      .subscribe(reading => this.latestReading = reading);
  }

  ngOnDestroy() {
    this.readingSubscription?.unsubscribe();
  }

  protected readonly title = signal('datacollector.client');
}
