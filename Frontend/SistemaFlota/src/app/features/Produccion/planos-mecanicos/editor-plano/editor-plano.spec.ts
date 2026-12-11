import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditorPlano } from './editor-plano';

describe('EditorPlano', () => {
  let component: EditorPlano;
  let fixture: ComponentFixture<EditorPlano>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditorPlano]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditorPlano);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
