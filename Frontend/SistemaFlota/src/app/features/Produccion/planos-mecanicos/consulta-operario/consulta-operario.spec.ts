import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConsultaOperario } from './consulta-operario';

describe('ConsultaOperario', () => {
  let component: ConsultaOperario;
  let fixture: ComponentFixture<ConsultaOperario>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConsultaOperario]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ConsultaOperario);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
