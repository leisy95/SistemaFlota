import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientesAsociados } from './clientes-asociados';

describe('ClientesAsociados', () => {
  let component: ClientesAsociados;
  let fixture: ComponentFixture<ClientesAsociados>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClientesAsociados]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClientesAsociados);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
