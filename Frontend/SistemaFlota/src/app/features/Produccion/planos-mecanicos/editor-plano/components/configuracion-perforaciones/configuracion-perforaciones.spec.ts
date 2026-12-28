import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConfiguracionPerforaciones } from './configuracion-perforaciones';

describe('ConfiguracionPerforaciones', () => {
  let component: ConfiguracionPerforaciones;
  let fixture: ComponentFixture<ConfiguracionPerforaciones>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfiguracionPerforaciones]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ConfiguracionPerforaciones);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
