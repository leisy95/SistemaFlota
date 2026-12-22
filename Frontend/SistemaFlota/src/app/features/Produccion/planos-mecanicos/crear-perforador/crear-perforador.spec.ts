import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CrearPerforador } from './crear-perforador';

describe('CrearPerforador', () => {
  let component: CrearPerforador;
  let fixture: ComponentFixture<CrearPerforador>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CrearPerforador]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CrearPerforador);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
