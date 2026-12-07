import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ListarCrispeta } from './listar-crispeta';

describe('ListarCrispeta', () => {
  let component: ListarCrispeta;
  let fixture: ComponentFixture<ListarCrispeta>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ListarCrispeta]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ListarCrispeta);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
