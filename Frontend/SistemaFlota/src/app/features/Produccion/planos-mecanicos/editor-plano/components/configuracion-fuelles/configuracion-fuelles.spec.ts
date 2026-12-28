import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConfiguracionFuelles } from './configuracion-fuelles';

describe('ConfiguracionFuelles', () => {
  let component: ConfiguracionFuelles;
  let fixture: ComponentFixture<ConfiguracionFuelles>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfiguracionFuelles]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ConfiguracionFuelles);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
