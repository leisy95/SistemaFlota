import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ListarInventarioUnidades } from './listar-inventario-unidades';

describe('ListarInventarioUnidades', () => {
  let component: ListarInventarioUnidades;
  let fixture: ComponentFixture<ListarInventarioUnidades>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ListarInventarioUnidades]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ListarInventarioUnidades);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
