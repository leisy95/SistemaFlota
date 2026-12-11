import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubirPlano } from './subir-plano';

describe('SubirPlano', () => {
  let component: SubirPlano;
  let fixture: ComponentFixture<SubirPlano>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubirPlano]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SubirPlano);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
