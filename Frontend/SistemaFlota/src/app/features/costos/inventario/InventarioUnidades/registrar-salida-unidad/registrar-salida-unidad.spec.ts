import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegistrarSalidaUnidad } from './registrar-salida-unidad';

describe('RegistrarSalidaUnidad', () => {
  let component: RegistrarSalidaUnidad;
  let fixture: ComponentFixture<RegistrarSalidaUnidad>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegistrarSalidaUnidad]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RegistrarSalidaUnidad);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
