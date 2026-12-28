import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InformacionBolsa } from './informacion-bolsa';

describe('InformacionBolsa', () => {
  let component: InformacionBolsa;
  let fixture: ComponentFixture<InformacionBolsa>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InformacionBolsa]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InformacionBolsa);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
