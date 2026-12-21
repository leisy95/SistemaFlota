import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InventarioCrispeta } from './inventario-crispeta';

describe('InventarioCrispeta', () => {
  let component: InventarioCrispeta;
  let fixture: ComponentFixture<InventarioCrispeta>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InventarioCrispeta]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InventarioCrispeta);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
