import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VistaPreviaPlano } from './vista-previa-plano';

describe('VistaPreviaPlano', () => {
  let component: VistaPreviaPlano;
  let fixture: ComponentFixture<VistaPreviaPlano>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VistaPreviaPlano]
    })
    .compileComponents();

    fixture = TestBed.createComponent(VistaPreviaPlano);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
