import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GestionPlanos } from './gestion-planos';

describe('GestionPlanos', () => {
  let component: GestionPlanos;
  let fixture: ComponentFixture<GestionPlanos>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GestionPlanos]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GestionPlanos);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
