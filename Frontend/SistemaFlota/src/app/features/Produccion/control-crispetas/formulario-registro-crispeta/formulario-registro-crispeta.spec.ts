import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FormularioRegistroCrispeta } from './formulario-registro-crispeta';

describe('FormularioRegistroCrispeta', () => {
  let component: FormularioRegistroCrispeta;
  let fixture: ComponentFixture<FormularioRegistroCrispeta>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormularioRegistroCrispeta]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FormularioRegistroCrispeta);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
