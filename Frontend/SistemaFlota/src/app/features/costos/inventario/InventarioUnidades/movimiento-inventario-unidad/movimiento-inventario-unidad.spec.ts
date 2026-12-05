import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MovimientoInventarioUnidad } from './movimiento-inventario-unidad';

describe('MovimientoInventarioUnidad', () => {
  let component: MovimientoInventarioUnidad;
  let fixture: ComponentFixture<MovimientoInventarioUnidad>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MovimientoInventarioUnidad]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MovimientoInventarioUnidad);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
