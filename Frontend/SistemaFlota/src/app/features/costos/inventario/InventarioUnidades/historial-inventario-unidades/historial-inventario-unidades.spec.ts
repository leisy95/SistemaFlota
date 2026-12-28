import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HistorialInventarioUnidades } from './historial-inventario-unidades';

describe('HistorialInventarioUnidades', () => {
  let component: HistorialInventarioUnidades;
  let fixture: ComponentFixture<HistorialInventarioUnidades>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HistorialInventarioUnidades]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HistorialInventarioUnidades);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
