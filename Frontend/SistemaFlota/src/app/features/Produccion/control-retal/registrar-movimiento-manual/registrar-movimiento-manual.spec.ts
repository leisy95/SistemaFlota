import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegistrarMovimientoManual } from './registrar-movimiento-manual';

describe('RegistrarMovimientoManual', () => {
  let component: RegistrarMovimientoManual;
  let fixture: ComponentFixture<RegistrarMovimientoManual>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegistrarMovimientoManual]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RegistrarMovimientoManual);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
