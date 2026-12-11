// Fill out your copyright notice in the Description page of Project Settings.


#include "TheShiftingMesh.h"

#include "Kismet/GameplayStatics.h"

// Sets default values
ATheShiftingMesh::ATheShiftingMesh()
{
	// Set this actor to call Tick() every frame.  You can turn this off to improve performance if you don't need it.
	PrimaryActorTick.bCanEverTick = true;
	// Create Mesh Component
	MeshComponent = CreateDefaultSubobject<UStaticMeshComponent>(TEXT("MeshComponent"));
	RootComponent = MeshComponent;
}

// Called when the game starts or when spawned
void ATheShiftingMesh::BeginPlay()
{
	Super::BeginPlay();
	// Set the default mesh
	if (MeshA)
	{
		MeshComponent->SetStaticMesh(MeshA);
	}
}


void ATheShiftingMesh::ChangeMesh()
{
	if (bUsingMeshA && MeshB)  // If using MeshA, switch to MeshB
	{
		MeshComponent->SetStaticMesh(MeshB);
		bUsingMeshA = false;
	}
	else if (!bUsingMeshA && MeshA)  // If using MeshB, switch back to MeshA
	{
		MeshComponent->SetStaticMesh(MeshA);
		bUsingMeshA = true;
	}
}

