import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AjusteInventarioUnidades } from './ajuste-inventario-unidades';

describe('AjusteInventarioUnidades', () => {
  let component: AjusteInventarioUnidades;
  let fixture: ComponentFixture<AjusteInventarioUnidades>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AjusteInventarioUnidades]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AjusteInventarioUnidades);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
