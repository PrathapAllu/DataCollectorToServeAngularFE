import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Subject, of } from 'rxjs';
import { App } from './app';
import { WeatherService } from './services/weather.service';
import { WeatherReading } from './models/weather-reading';

describe('App', () => {
  let component: App;
  let fixture: ComponentFixture<App>;
  let readings$: Subject<WeatherReading>;
  let weatherServiceSpy: jasmine.SpyObj<WeatherService>;

  const mockReading: WeatherReading = {
    city: 'New York',
    temperature: 21.5,
    status: 'Sunny',
    timestamp: '2026-08-09T12:00:00Z'
  };

  beforeEach(async () => {
    readings$ = new Subject<WeatherReading>();
    weatherServiceSpy = jasmine.createSpyObj<WeatherService>(
      'WeatherService',
      ['getCities', 'getLatest'],
      { readings$: readings$.asObservable() }
    );
    weatherServiceSpy.getCities.and.returnValue(of([]));
    weatherServiceSpy.getLatest.and.returnValue(of(mockReading));

    await TestBed.configureTestingModule({
      declarations: [App],
      providers: [{ provide: WeatherService, useValue: weatherServiceSpy }]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(App);
    component = fixture.componentInstance;
  });

  it('should create the app', () => {
    expect(component).toBeTruthy();
  });

  it('should display incoming hub updates as they arrive', () => {
    component.ngOnInit();

    readings$.next(mockReading);
    expect(component.latestReading).toEqual(mockReading);

    const nextReading: WeatherReading = { ...mockReading, city: 'Los Angeles', temperature: 30 };
    readings$.next(nextReading);
    expect(component.latestReading).toEqual(nextReading);
  });

  it('should unsubscribe on destroy', () => {
    component.ngOnInit();
    component.ngOnDestroy();

    readings$.next(mockReading);
    expect(component.latestReading).toBeNull();
  });
});
